namespace CargoTrack.Entity.Entities.Enums
{
    public enum CargoStatus
    {
        Received = 1,                       // Kargo Teslim Alındı (gönderici şubesinde kabul edildi)
        InTransferCenter = 2,               // Transfer Merkezinde
        DispatchedFromTransferCenter = 3,   // Transfer Merkezinden Çıktı (varış şubesine yola çıktı)
        ArrivedAtDeliveryBranch = 4,        // Varış Şubesine Ulaştı
        OutForDelivery = 5,                 // Dağıtıma Çıktı
        Delivered = 6                       // Teslim Edildi
    }
}
