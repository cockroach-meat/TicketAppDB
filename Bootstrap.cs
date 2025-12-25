using System;
using System.Windows.Forms;

using TicketApp.Core;
using TicketApp.Components;

namespace TicketApp {
    static class Bootstrap {
        public static void LaunchApp(){
            ComponentManager manager = new();
            manager.AddComponent<IDataProvider>(new DataProviderComponent());
            manager.AddComponent<IFileDialog>(new FileDialogComponent());
            manager.AddComponent<IMessageDialog>(new MessageDialogComponent());
            manager.AddComponent<IMainFormView>(new MainFormViewComponent());
            manager.AddComponent<IMainFormController>(new MainFormControllerComponent());
        
            Application.Run();
        }
    }
}