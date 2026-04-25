using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace DVLD_Project_V1.Global_Classes
{
    public class clsUtil
    {


        public static bool CreateFolderIfDoesNotExist(string FolderPath)
        {

            if (!Directory.Exists(FolderPath))
            {

                try
                {

                    Directory.CreateDirectory(FolderPath);
                    return true;
                }
                catch(Exception ex) 
                {
                    MessageBox.Show("Error Creating Folder !" + ex.Message);
                    return false;

                }
            }
            return true;


        }




        public static string GenerateGUID()
        {
            Guid guid = Guid.NewGuid();
            return guid.ToString(); 
        }




        public static string ReplaceFileWithGUID(string SourceFile)
        {
            
            string FileName=SourceFile;
            FileInfo file = new FileInfo(FileName);
            string extn = file.Extension;   
            return GenerateGUID() + extn;


        }


        public static bool CopyImageToPrjectImagesFolder(ref string SourceimageFile)
        {


            string DestinationFolder = @"C:\DVLD-People-Images1\";

            if(!CreateFolderIfDoesNotExist(DestinationFolder))
            {
                return false;
            }


            string DestinationFile=DestinationFolder+ReplaceFileWithGUID(SourceimageFile);

            try
            {
                File.Copy(SourceimageFile, DestinationFile,true);
            }
            catch (IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            //  ببساطة: نحدث المتغير الأصلي ليحتوي على اسم الملف الجديد.

            // sourceFileليه؟ لأن أي كود بعد ما ينادي الدالة، لما يستخدم
            // هيشتغل على النسخة الجديدة اللي في مجلد المشروع، مش على النسخة القديمة في مكانها الأصلي.

            SourceimageFile = DestinationFile;
            return true;


        }






















    }
}
