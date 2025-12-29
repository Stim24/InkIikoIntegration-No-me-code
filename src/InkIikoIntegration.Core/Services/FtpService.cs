using InkIikoIntegration.Core.Configuration;
using InkIikoIntegration.Core.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using log4net;
using System.Security.Policy;
using System.IO.Pipes;
using InkIikoIntegration.Core.IikoBack.Dto;


namespace InkIikoIntegration.Core.Services
{
    public class FtpService
    {
        private string _tmpPath;

        private readonly ServiceConfiguration _configuration;
        private readonly ILog _log;

        public FtpService(ServiceConfiguration configuration)
        {
            _log = LogManager.GetLogger(typeof(FtpService));
            _configuration = configuration;
            _tmpPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "INKIIKO");
            NormilizeTempDirectory(_tmpPath);
            NormilizeFtpDirectory("");
        }

        public XmlCustomerFile DeserializeFile(string filePath)
        {
            var serializer = new XmlSerializer(typeof(XmlCustomerFile));

            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                var file = (XmlCustomerFile)serializer.Deserialize(stream);
                return file;
            }
        }


        public XmlCustomerFile DiffCustomers()
        {
            try
            {
                var files = GetFiles("");

                string exportFile = $"TS_IDS_2_{_configuration.OrganizationOgrn}.xml";

                if (files.Contains(exportFile) == false)
                {
                    throw new Exception($"На FTP не найден файл иморта гостей {exportFile}");
                }

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create($"{_configuration.FtpUrl}/{exportFile}");

                request.Credentials = new NetworkCredential(_configuration.FtpLogin, _configuration.FtpPassword);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.KeepAlive = false;
                request.UseBinary = true;

                FtpWebResponse response = (FtpWebResponse)request.GetResponse();


                Stream responseStream = response.GetResponseStream();

                string tmpExportFile = $"TS_IDS_2_{_configuration.OrganizationOgrn}_{Guid.NewGuid()}.xml";

                string tmpExportFileFullPath = Path.Combine(_tmpPath, tmpExportFile);

                FileStream fs = new FileStream(tmpExportFileFullPath, FileMode.Create);

                //Буфер для считываемых данных
                byte[] buffer = new byte[64];
                int size = 0;

                while ((size = responseStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    fs.Write(buffer, 0, size);

                }
                fs.Close();
                response.Close();


                string oldExportFilePath = Path.Combine(_tmpPath, exportFile);

                var newFileObject = DeserializeFile(tmpExportFileFullPath);
                newFileObject.TmpFilePath = tmpExportFileFullPath;
                newFileObject.FilePath = oldExportFilePath;

                if (File.Exists(oldExportFilePath) == false)
                {
                    _log.Info($"Не найден предидущий файл импорта, загружаем всех гостей полность, в количестве {newFileObject.Employees.Count} ");
                    return newFileObject;
                }

                var oldFileObject = DeserializeFile(oldExportFilePath);

                XmlCustomerFile result = new XmlCustomerFile() { Code = newFileObject.Code, TmpFilePath = newFileObject.TmpFilePath, FilePath = newFileObject.FilePath};
                result.Employees = new List<XmlCustomerFile.Employee>();


                foreach (var empl in newFileObject.Employees)
                {
                    var item = oldFileObject.Employees.FirstOrDefault(x => x.EmployeeUid == empl.EmployeeUid && x.Code.Trim() == empl.Code.Trim());

                    if (item == null)
                    {
                        _log.Info($"В старом файле экспорта не найден элмент с УИДСотрудника=>{empl.EmployeeUid}, Код=>{empl.Code}. Добавляем к коллекцию экспорта");
                        result.Employees.Add(empl);
                        continue;
                    }
                    else
                    {
                        _log.Debug($"Существующий объект: {item}");

                        _log.Debug($"Новый объект: {empl}");

                        if (empl.Code.Trim() != item.Code.Trim())
                        {
                            result.Employees.Add(empl);
                            continue;
                        }
                        if (empl.LastName != item.LastName)
                        {
                            result.Employees.Add(empl);
                            continue;
                        }
                        if (empl.Name != item.Name)
                        {
                            result.Employees.Add(empl);
                            continue;
                        }
                        if (empl.MiddleName != item.MiddleName)
                        {
                            result.Employees.Add(empl);
                            continue;
                        }
                        if (empl.PassNumber != item.PassNumber)
                        {
                            result.Employees.Add(empl);
                            continue;
                        }
                        if (empl.EmployeeUid != item.EmployeeUid)
                        {
                            result.Employees.Add(empl);
                            continue;
                        }
                        if (empl.DismissDate != item.DismissDate)
                        {
                            result.Employees.Add(empl);
                            continue;
                        }
                        if (empl.Ogrn != item.Ogrn)
                        {
                            result.Employees.Add(empl);
                            continue;
                        }

                        _log.Info($"Объект не изменился");
                    }
                }

                return result;

            }
            catch (Exception e)
            {
                _log.Error(e);
                throw;
            }
        }


        public XmlCustomerFile DownloadCustomers()
        {
            try
            {
                var files = GetFiles("");

                string custFile = $"TS_IDS_2_{_configuration.OrganizationOgrn}.xml";

                //string custFile = $"TS_IDS_{_configuration.OrganizationOgrn}.xml";

                if (files.Contains(custFile) == false)
                {
                    throw new Exception($"На FTP не найден файл иморта гостей {custFile}");
                }

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create($"{_configuration.FtpUrl}/{custFile}");

                request.Credentials = new NetworkCredential(_configuration.FtpLogin, _configuration.FtpPassword);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.KeepAlive = false;
                request.UseBinary = true;
                
                FtpWebResponse response = (FtpWebResponse)request.GetResponse();

                
                Stream responseStream = response.GetResponseStream();

                string newFilePath = Path.Combine(_tmpPath, custFile);
                
                FileStream fs = new FileStream(newFilePath, FileMode.Create);

                //Буфер для считываемых данных
                byte[] buffer = new byte[64];
                int size = 0;

                while ((size = responseStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    fs.Write(buffer, 0, size);

                }
                fs.Close();
                response.Close();

                var result = DeserializeFile(newFilePath);
                return result;
            }
            catch (Exception e)
            {
                _log.Error(e);
                throw;
            }
        }

        public List<XmlCustomerFile.Employee> GetCurrentCustomers()
        {
            try
            {
                string custFile = $"TS_IDS_2_{_configuration.OrganizationOgrn}.xml";
                string filePath = Path.Combine(_tmpPath, custFile);

                if (File.Exists(filePath) == false)
                {
                    return null;
                }

                var result = DeserializeFile(filePath);

                return result.Employees;
            }
            catch (Exception e)
            {
                _log.Error(e);
                return null;
            }
        }

        public void AddFile(string path, string fileName, ExportTransaction export)
        {
            string dir = Path.Combine(_tmpPath, path);

            if (Directory.Exists(dir) == false)
            {
                Directory.CreateDirectory(dir);
            }

            string filePath = Path.Combine(_tmpPath, path, fileName);

            _log.Debug($"add file {fileName} to {dir}");

            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("ec", "http://inkrsk.ru");

            XmlSerializer serializer = new XmlSerializer(typeof(ExportTransaction));

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, export, ns);
            }
        }


        public void ZipFiles(string path, string fileName)
        {
            string dirRoot = Path.Combine(_tmpPath, path);
            if (Directory.Exists(dirRoot) == false)
            {
                Directory.CreateDirectory(dirRoot);
            }
            
            string[] filesToZip = Directory.GetFiles(dirRoot, "*.xml", SearchOption.AllDirectories);

            string zipFileName = string.Format($"{fileName}.zip", DateTime.Now);

            using (MemoryStream zipMS = new MemoryStream())
            {
                using (ZipArchive zipArchive = new ZipArchive(zipMS, ZipArchiveMode.Create, true))
                {
                    foreach (string fileToZip in filesToZip)
                    {
                        
                        if (new FileInfo(fileToZip).Extension == ".zip")
                        {
                            continue;
                        }

                        byte[] fileToZipBytes = File.ReadAllBytes(fileToZip);
                        ZipArchiveEntry zipFileEntry = zipArchive.CreateEntry(fileToZip.Replace(dirRoot, "").Replace("\\", ""));

                        using (Stream zipEntryStream = zipFileEntry.Open())
                        using (BinaryWriter zipFileBinary = new BinaryWriter(zipEntryStream))
                        {
                            zipFileBinary.Write(fileToZipBytes);
                        }
                    }
                }

                
                string zipFileFullPath = Path.Combine(dirRoot, zipFileName);
                
                using (FileStream finalZipFileStream = new FileStream(zipFileFullPath, FileMode.Create))
                {
                    zipMS.Seek(0, SeekOrigin.Begin);
                    zipMS.CopyTo(finalZipFileStream);
                }


                _log.Info($"Выгрузка файла архива транзакций => {zipFileName} ");

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create($"{_configuration.FtpUrl}/{zipFileName}");

                request.Credentials = new NetworkCredential(_configuration.FtpLogin, _configuration.FtpPassword);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.KeepAlive = false;
                request.UseBinary = true;


                Stream requestStream = request.GetRequestStream();
                byte[] bytes = System.IO.File.ReadAllBytes(zipFileFullPath);

                requestStream.Write(bytes, 0, bytes.Length);
                requestStream.Close();

                _log.Info($"Выгрузка файла завершена");

            }

            System.IO.DirectoryInfo di = new DirectoryInfo(dirRoot);

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                dir.Delete(true);
            }


            Directory.Delete(dirRoot);
        }


        public void UploadShiftFile(ExportTransaction export, string fileName)
        {
            try
            {

                _log.Info($"Выгрузка файла транзакций => {fileName} ");

                string newFile = $"{Guid.NewGuid()}.xml";

                string newFilePath = Path.Combine(_tmpPath, newFile);

                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("ec", "http://inkrsk.ru");
                
                XmlSerializer serializer = new XmlSerializer(typeof(ExportTransaction));

                using (StreamWriter writer = new StreamWriter(newFilePath))
                {
                    serializer.Serialize(writer, export, ns);
                }

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create($"{_configuration.FtpUrl}/{fileName}");

                request.Credentials = new NetworkCredential(_configuration.FtpLogin, _configuration.FtpPassword);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.KeepAlive = false;
                request.UseBinary = true;


                Stream requestStream = request.GetRequestStream();
                byte[] bytes = System.IO.File.ReadAllBytes(newFilePath);

                requestStream.Write(bytes, 0, bytes.Length);
                requestStream.Close();

                _log.Info($"Выгрузка файла завершена");

            }
            catch (Exception e)
            {
                _log.Error(e);
                throw;
            }
        }

        private string [] GetFiles(string path)
        {
            string[] downloadFiles;
            StringBuilder result = new StringBuilder();
            WebResponse response = null;
            StreamReader reader = null;

            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create($"{_configuration.FtpUrl}/{path}");
                //request.UseBinary = true;
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.Credentials = new NetworkCredential(_configuration.FtpLogin, _configuration.FtpPassword);
                //request.KeepAlive = false;
                //request.UsePassive = false;
                request.EnableSsl = false;
                response = request.GetResponse();
                reader = new StreamReader(response.GetResponseStream());
                string line = reader.ReadLine();
                while (line != null)
                {
                    result.Append(line);
                    result.Append("\n");
                    line = reader.ReadLine();
                }
                result.Remove(result.ToString().LastIndexOf('\n'), 1);
                return result.ToString().Split('\n');
            }
            catch (Exception ex)
            {
                if (reader != null)
                {
                    reader.Close();
                }
                if (response != null)
                {
                    response.Close();
                }
                downloadFiles = null;
                return downloadFiles;
            }
        }


        private void NormilizeTempDirectory(string path)
        {
            if (Directory.Exists(path) == false)
            {
                Directory.CreateDirectory(path);
            }
        }


        private void NormilizeFtpDirectory(string path)
        {
            //if (path == null || path == "")
            //{
            //    path = "/";
            //}

            //try
            //{
            //    var ftpRequest = CreateRequest("");
            //    ftpRequest.Method = WebRequestMethods.Ftp.ListDirectoryDetails;

            //    var ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();

            //    string content = "";

            //    StreamReader sr = new StreamReader(ftpResponse.GetResponseStream(), System.Text.Encoding.ASCII);
            //    content = sr.ReadToEnd();
            //    sr.Close();
            //    ftpResponse.Close();

            //    DirectoryListParser parser = new DirectoryListParser(content);
            //    var dir0 = parser.DirectoryList.FirstOrDefault(x => x.Name == TRANSACTIONS_PATH);

            //    if (string.IsNullOrEmpty(dir0.Name))
            //    {
            //        CreateDirectory(TRANSACTIONS_PATH);
            //    }

            //    var dir1 = parser.DirectoryList.FirstOrDefault(x => x.Name == CUSTOMERS_PATH);

            //    if (string.IsNullOrEmpty(dir1.Name))
            //    {
            //        CreateDirectory(CUSTOMERS_PATH);
            //    }

            //}
            //catch (Exception e)
            //{
            //    _log.Error(e.ToString());
            //}
        }

        private void CreateDirectory(string folderName)
        {
            FtpWebRequest ftpRequest = CreateRequest(folderName);
            ftpRequest.Method = WebRequestMethods.Ftp.MakeDirectory;

            FtpWebResponse ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();
            ftpResponse.Close();
        }

        private void UploadFile(string path, string fileName)
        {
            string shortName = Path.GetFileName(fileName);

            _log.Info($"Отправка файла {shortName} на Ftp сервер {_configuration.FtpUrl}");

            FileStream uploadedFile = new FileStream(fileName, FileMode.Open, FileAccess.Read);

            var ftpRequest = CreateRequest($"{path}/{shortName}");
            ftpRequest.Method = WebRequestMethods.Ftp.UploadFile;

            byte[] file_to_bytes = new byte[uploadedFile.Length];

            uploadedFile.Read(file_to_bytes, 0, file_to_bytes.Length);

            uploadedFile.Close();

            Stream writer = ftpRequest.GetRequestStream();

            writer.Write(file_to_bytes, 0, file_to_bytes.Length);
            writer.Close();

            _log.Info($"Файл {shortName} успешно отправлен");
        }


        private FtpWebRequest CreateRequest(string path)
        {
            FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create($"{_configuration.FtpUrl}/{path}");

            ftpRequest.Credentials = new NetworkCredential(_configuration.FtpLogin, _configuration.FtpPassword);
            

            return ftpRequest;
        }
    }
}
