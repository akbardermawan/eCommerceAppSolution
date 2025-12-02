namespace eCommerceApp.Application.DTOs
{
    public record OrderResponse(
        bool Success = false,
        string Message = "",
        Guid? OrderId = null
    );
}
