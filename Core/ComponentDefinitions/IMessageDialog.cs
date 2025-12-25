using System;

namespace TicketApp.Core {
    public interface IMessageDialog : IComponent {
        public void ShowInfo(string title, string message);
        public void ShowError(string title, string message);
    }
}