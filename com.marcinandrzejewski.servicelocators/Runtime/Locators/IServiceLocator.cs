using MA.ServiceLocators.Results;

namespace MA.ServiceLocators.Locators
{
    public interface IServiceLocator
    {
        public EResultFlag TryRegisterService<ServiceInterfaceT>(ServiceInterfaceT service) where ServiceInterfaceT : class;

        public EResultFlag TryUnregisterService<ServiceInterfaceT>() where ServiceInterfaceT : class;

        public EResultFlag TryGetService<ServiceInterfaceT>(out ServiceInterfaceT service) where ServiceInterfaceT : class;
    }
}
