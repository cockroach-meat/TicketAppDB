using System;
using System.Windows.Forms;

using TicketApp.Core;

namespace TicketApp.Components {
    public class FileDialogComponent : Component, IFileDialog {
        public string OpenSaveDialog(string filter){
            SaveFileDialog dialog = new();
            dialog.Filter = filter;
            dialog.FilterIndex = 1;
            dialog.ShowHelp = true;

            if(dialog.ShowDialog() == DialogResult.OK){
                return dialog.FileName;
            }

            return null;
        }
    }
}