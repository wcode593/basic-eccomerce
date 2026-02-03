namespace dv_apicommerce.Messages;

public class ErrorMessage
{
    public static string ProductNotFound(string reference, int id) => $"{reference.ToUpper()} with id: {id} not found.";
}
