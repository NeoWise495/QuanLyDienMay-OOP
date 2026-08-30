using Infrastructure;
using System;
using System.Windows.Forms;

namespace Presentation
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            DatabaseSeeder.SeedData();
            while (true)
            {
                FormDangNhap frmLogin = new FormDangNhap();

                if (frmLogin.ShowDialog() == DialogResult.OK)
                {
                    var user = frmLogin.NguoiDungHienTai;

                    frmLogin.Dispose();

                    FormMain frmMain = new FormMain(user);
                    System.Windows.Forms.Application.Run(frmMain);

                    if (frmMain.IsDangXuat)
                    {
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }
            }
        }
    }
}