using System;
using System.Windows.Forms;

using TicketApp.Core;

namespace TicketApp.Components {
    public class MessageDialogComponent : Component, IMessageDialog {
        public void ShowInfo(string title, string message){
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ShowError(string title, string message){
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}