#if MA_SINGLETONS
using MA.ServiceLocators.Locators;
using MA.Singletons;

namespace MA.ServiceLocators.Singletons
{
    public class ServiceLocatorSingleton : SingletonGeneric<IServiceLocator, ServiceLocator> { }
}
#endif