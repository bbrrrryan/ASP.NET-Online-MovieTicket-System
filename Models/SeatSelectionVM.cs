namespace Demo.Models;

public class SeatSelectionVM
{
    public ShowTime ShowTime { get; set; }

    public Person Person { get; set; }
    public List<SeatViewModel> SeatLayout { get; set; }
}

public class SeatViewModel
{
    public int SeatId { get; set; }
    public int SeatRow { get; set; }
    public int SeatColumn { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsPendingPayment { get; set; }
    public bool IsUnderMaintenance { get; set; }
}



