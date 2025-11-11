
namespace Omnex_Service
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.RefitokFlutterwave_ServiceProcessInstaller = new System.ServiceProcess.ServiceProcessInstaller();
            this.RefitokFlutterwave_ServiceInstaller = new System.ServiceProcess.ServiceInstaller();
            // 
            // RefitokFlutterwave_ServiceProcessInstaller
            // 
            this.RefitokFlutterwave_ServiceProcessInstaller.Account = System.ServiceProcess.ServiceAccount.LocalSystem;
            this.RefitokFlutterwave_ServiceProcessInstaller.Password = null;
            this.RefitokFlutterwave_ServiceProcessInstaller.Username = null;
            // 
            // RefitokFlutterwave_ServiceInstaller
            // 
            this.RefitokFlutterwave_ServiceInstaller.Description = "This Service send Refitok Transaction to Flutterwave Partner";
            this.RefitokFlutterwave_ServiceInstaller.DisplayName = "RefitokFlutterwave_TransactionService";
            this.RefitokFlutterwave_ServiceInstaller.ServiceName = "RefitokFlutterwave_TransactionService";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] {
            this.RefitokFlutterwave_ServiceProcessInstaller,
            this.RefitokFlutterwave_ServiceInstaller});

        }

        #endregion

        private System.ServiceProcess.ServiceProcessInstaller RefitokFlutterwave_ServiceProcessInstaller;
        private System.ServiceProcess.ServiceInstaller RefitokFlutterwave_ServiceInstaller;
    }
}