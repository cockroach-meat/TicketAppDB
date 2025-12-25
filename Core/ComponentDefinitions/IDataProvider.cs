using System;
using System.Collections.Generic;

namespace TicketApp.Core {
    public interface IDataProvider : IComponent {
        public IEnumerable<Ticket> GetTickets();
        public void ApplyFilter(Func<Ticket,bool> filter);
        public void ResetFilter();
        public void ExportData();
    }

    public class Ticket {
        public string PassengerName;
        public string FlightNumber;
        public string DepartureTime;
        public string TicketClass;
    }
}