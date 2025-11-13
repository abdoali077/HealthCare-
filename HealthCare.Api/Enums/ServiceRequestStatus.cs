namespace HealthCare.Api.Enums
{
    // Status machine لكل طلب خدمة
    public enum ServiceRequestStatus
    {
        Draft,
        PendingAdminApproval,
        RejectedByAdmin,
        PendingNurseAcceptance,
        NurseDeclined,
        PendingAlternativeAssignment,
        Assigned, // AcceptedByNurse
        InProgress,
        Completed,
        CancelledByUser,
        CancelledByNurse,
        CancelledByAdmin,
        PaymentPending,
        Closed,
        DisputeOpened
    }
}
