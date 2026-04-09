using System;

namespace InventorySystem.Models
{
    public class TransactionRecord
    {
        public int Id { get; private set; }
        public string Action { get; private set; }
        public string Details { get; private set; }
        public DateTime Date { get; private set; }
        public string PerformedBy { get; private set; }

        public TransactionRecord(int id, string action, string details, string performedBy)
        {
            Id = id;
            Action = action;
            Details = details;
            Date = DateTime.Now;
            PerformedBy = performedBy;
        }

        public override string ToString()
        {
            return string.Format("  [{0}] {1}  |  {2,-18}  |  {3}  |  By: {4}",
                Id, Date.ToString("yyyy-MM-dd HH:mm"), Action, Details, PerformedBy);
        }
    }
}
