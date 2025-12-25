using System;
using System.Collections.Generic;

namespace TicketApp.Core {
    public interface IMainFormView : IComponent {
        public void DisplayTicketsData();
        public void SetApplyButtonClickEvent(Action<string, string> handler);
        public void SetExportButtonClickEvent(Action handler);
    }
}