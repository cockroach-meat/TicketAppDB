using System;
using System.IO;

using TicketApp.Core;

namespace TicketApp.Components {
    public class MainFormControllerComponent : Component, IMainFormController {
        IDataProvider dataProvider;
        IMainFormView mainFormView;
        IFileDialog fileDialog;
        IMessageDialog messageDialog;
        
        public override void Initialize(){
            dataProvider = Manager.GetComponent<IDataProvider>();
            mainFormView = Manager.GetComponent<IMainFormView>();
            fileDialog = Manager.GetComponent<IFileDialog>();
            messageDialog = Manager.GetComponent<IMessageDialog>();

            mainFormView.DisplayTicketsData();
            mainFormView.SetApplyButtonClickEvent(OnApplyButtonClicked);
            mainFormView.SetExportButtonClickEvent(OnExportButtonClicked);
        }

        void OnApplyButtonClicked(string nameFilter, string flightNumberFilter){
            dataProvider.ResetFilter();
            dataProvider.ApplyFilter(ticket=>ticket.PassengerName.ToLower().Contains(nameFilter.ToLower()) && ticket.FlightNumber.ToLower().Contains(flightNumberFilter.ToLower()));
            mainFormView.DisplayTicketsData();
        }

        void OnExportButtonClicked(){
            try{
                dataProvider.ExportData();
                messageDialog.ShowInfo("Ticket App", "Данные успешно экспортированы");
            }catch(Exception ex){
                messageDialog.ShowError("Ticket App", ex.Message);
            }
        }
    }
}