using MA.ServiceLocators.Results;
using System;
using System.Collections.Generic;

namespace MA.ServiceLocators.Locators
{
    public class ServiceLocator : IServiceLocator
    {
        private Dictionary<Type, object> _typeToServiceDict;

        public ServiceLocator() => _typeToServiceDict = new Dictionary<Type, object>();

        public EResultFlag TryRegisterService<ServiceInterfaceT>(ServiceInterfaceT service) where ServiceInterfaceT : class
        {
            if (service == null)
                return EResultFlag.InvalidServiceData;

            Type type = typeof(ServiceInterfaceT);

            if (_typeToServiceDict.TryAdd(type, service))
                return EResultFlag.None;
            else
                return EResultFlag.ServiceAlreadyRegistered;
        }

        public EResultFlag TryUnregisterService<ServiceInterfaceT>() where ServiceInterfaceT : class
        {
            Type type = typeof(ServiceInterfaceT);

            if (_typeToServiceDict.Remove(type))
                return EResultFlag.None;
            else
                return EResultFlag.ServiceNotRegistered;
        }

        public EResultFlag TryGetService<ServiceInterfaceT>(out ServiceInterfaceT service) where ServiceInterfaceT : class
        {
            Type type = typeof(ServiceInterfaceT);

            if (_typeToServiceDict.TryGetValue(type, out object serviceObject))
            {
                service = (ServiceInterfaceT)serviceObject;

                return EResultFlag.None;
            }
            else
            {
                service = null;

                return EResultFlag.ServiceNotRegistered;
            }
        }
    }
}
