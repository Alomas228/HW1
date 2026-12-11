namespace OrderReport.BusinessLogic.Exceptions;

public class ClientNotFoundException : Exception
{
    public ClientNotFoundException(long clientId)
        : base($"Клиент с ID {clientId} не найден.")
    {
    }
}
