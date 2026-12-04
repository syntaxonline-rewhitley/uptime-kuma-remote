namespace UptimeKumaRemoteServices.Abstractions
{
    public interface ICommandHandler<TCommand, TResultType> where TCommand : ICommand<TResultType>
    {
        Task<TResultType> HandleAsync(TCommand command);
    }
}
