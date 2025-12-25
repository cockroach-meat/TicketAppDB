using System;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Generic;

using TicketApp.Core;

namespace TicketApp.Components {
    public class DataProviderComponent : Component, IDataProvider {
        List<Ticket> tickets = new();
        List<Ticket> ticketsBackup = new();
        readonly string connectionString = ConfigurationManager.ConnectionStrings["dbConnection"].ConnectionString;

        public override void Initialize(){
            using(SqlConnection conn = new(connectionString)){
                conn.Open();

                string query = "USE TicketDB; SELECT PassengerName, FlightNumber, DepartureTime, TicketClass FROM Tickets;";
                using(SqlCommand cmd = new(query, conn)){
                    using(SqlDataReader reader = cmd.ExecuteReader()){
                        while(reader.Read()){
                            Ticket ticket = new();

                            ticket.PassengerName = reader[0].ToString();
                            ticket.FlightNumber = reader[1].ToString();
                            ticket.DepartureTime = reader[2].ToString();
                            ticket.TicketClass = reader[3].ToString();

                            tickets.Add(ticket);
                        }
                    }
                }
            }

            ticketsBackup.AddRange(tickets);
        }

        public IEnumerable<Ticket> GetTickets(){
            return tickets;
        }

        public void ApplyFilter(Func<Ticket,bool> filter){
            tickets = tickets.Where(filter).ToList();
        }

        public void ResetFilter(){
            tickets.Clear();
            tickets.AddRange(ticketsBackup);
        }

        public void ExportData(){
            using(SqlConnection conn = new(connectionString)){
                conn.Open();

                using(SqlCommand cmd = new("USE TicketDB; DELETE FROM Tickets;", conn)){
                    cmd.ExecuteNonQuery();
                }

                foreach(var ticket in tickets){
                    string query = "USE TicketDB; INSERT INTO Tickets (PassengerName, FlightNumber, DepartureTime, TicketClass) VALUES (@PassengerName, @FlightNumber, @DepartureTime, @TicketClass);";
                    using(SqlCommand cmd = new(query, conn)){
                        cmd.Parameters.AddWithValue("@PassengerName", ticket.PassengerName);
                        cmd.Parameters.AddWithValue("@FlightNumber", ticket.FlightNumber);
                        cmd.Parameters.AddWithValue("@DepartureTime", ticket.DepartureTime);
                        cmd.Parameters.AddWithValue("@TicketClass", ticket.TicketClass);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}