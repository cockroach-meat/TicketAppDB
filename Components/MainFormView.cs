using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

using TicketApp.Core;

namespace TicketApp.Components {
    public class MainFormViewComponent : Component, IMainFormView {
        Form form = new();
        DataGridView dgwData = new();
        IDataProvider dataProvider = null;

        Action<string, string> applyHandler = null;
        Action exportHandler = null;
        
        public override void Initialize(){
            dataProvider = Manager.GetComponent<IDataProvider>();

            form.SuspendLayout();

            form.Text = "Ticket App";
            form.ClientSize = new Size(500, 600);

            TableLayoutPanel tlpMain = new();
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.RowCount = 7;
            tlpMain.ColumnCount = 1;

            TableLayoutPanel tlpHeader = new();
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.RowCount = 3;
            tlpHeader.ColumnCount = 3;

            Label lblFilterByName = new();
            lblFilterByName.Text = "Фильтр по имени: ";
            lblFilterByName.AutoSize = true;
            tlpHeader.SetCellPosition(lblFilterByName, new TableLayoutPanelCellPosition(0, 0));

            TextBox tbFilterByName = new();
            tbFilterByName.Dock = DockStyle.Fill;
            tlpHeader.SetColumnSpan(tbFilterByName, 2);
            tlpHeader.SetCellPosition(tbFilterByName, new TableLayoutPanelCellPosition(1, 0));

            Label lblFilterByFlightNumber = new();
            lblFilterByFlightNumber.Text = "Фильтр по номеру рейса:";
            lblFilterByFlightNumber.AutoSize = true;
            tlpHeader.SetCellPosition(lblFilterByFlightNumber, new TableLayoutPanelCellPosition(0, 1));

            TextBox tbFilterByFlightNumber = new();
            tbFilterByFlightNumber.Dock = DockStyle.Fill;
            tlpHeader.SetColumnSpan(tbFilterByFlightNumber, 2);
            tlpHeader.SetCellPosition(tbFilterByFlightNumber, new TableLayoutPanelCellPosition(1, 1));

            FlowLayoutPanel flpButtons = new();
            flpButtons.Dock = DockStyle.Fill;
            flpButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            tlpHeader.SetColumnSpan(flpButtons, 3);
            tlpHeader.SetCellPosition(flpButtons, new TableLayoutPanelCellPosition(0, 2));

            Button btnApply = new();
            btnApply.Text = "Применить";
            btnApply.AutoSize = true;

            btnApply.Click += (s, e)=>{
                if(applyHandler != null) applyHandler.Invoke(tbFilterByName.Text, tbFilterByFlightNumber.Text);
            };

            Button btnExport = new();
            btnExport.Text = "Экспорт";
            btnExport.AutoSize = true;

            btnExport.Click += (s, e)=>{
                if(exportHandler != null) exportHandler.Invoke();
            };

            flpButtons.Controls.AddRange(new Control[]{ btnApply, btnExport });
            tlpHeader.Controls.AddRange(new Control[]{ lblFilterByName, tbFilterByName, lblFilterByFlightNumber, tbFilterByFlightNumber, flpButtons });

            Panel pnlData = new();
            pnlData.Dock = DockStyle.Fill;
            tlpMain.SetRowSpan(pnlData, 6);
        
            dgwData.Dock = DockStyle.Fill;
            pnlData.Controls.Add(dgwData);

            var nameCol = new DataGridViewColumn();
            nameCol.HeaderText = "Имя пассажира";
            nameCol.ReadOnly = true;
            nameCol.CellTemplate = new DataGridViewTextBoxCell();

            var flightCol = new DataGridViewColumn();
            flightCol.HeaderText = "Номер рейса";
            flightCol.ReadOnly = true;
            flightCol.CellTemplate = new DataGridViewTextBoxCell();

            dgwData.Columns.Add(nameCol);
            dgwData.Columns.Add(flightCol);

            tlpMain.Controls.Add(tlpHeader);
            tlpMain.Controls.Add(pnlData);
            form.Controls.Add(tlpMain);

            form.Closed += (s, e)=>{
                Application.Exit();
            };

            form.ResumeLayout();
            form.Show();
        }

        public void DisplayTicketsData(){
            var tickets = dataProvider.GetTickets();

            dgwData.Rows.Clear();
            //dgwData.Rows.Add();

            int i = 0, count = tickets.Count() - 1;
            foreach(var ticket in tickets){
                //MessageBox.Show($"{ticket.PassengerName} -> {ticket.FlightNumber}");
                if(i != count) dgwData.Rows.Add();
                var row = dgwData.Rows[i];
                row.Cells[0].Value = ticket.PassengerName;
                row.Cells[1].Value = ticket.FlightNumber;
                i++;
            }
        }

        public void SetApplyButtonClickEvent(Action<string, string> handler){
            applyHandler = handler;
        }

        public void SetExportButtonClickEvent(Action handler){
            exportHandler = handler;
        }
    }
}