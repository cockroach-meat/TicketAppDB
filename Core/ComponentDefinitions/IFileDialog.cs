using System;

namespace TicketApp.Core {
    public interface IFileDialog : IComponent {
        public string OpenSaveDialog(string filter);
    }
}