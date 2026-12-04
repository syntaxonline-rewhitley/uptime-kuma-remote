namespace UptimeKumaRemoteServices.Commands
{
    public interface ICommandHandler<TCommand, TResultType> where TCommand : ICommand<TResultType>
    {
        Task<TResultType> HandleAsync(TCommand command);
    }
}
