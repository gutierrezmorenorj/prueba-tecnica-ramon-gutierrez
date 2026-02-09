using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CleanArchitecture.PracticalTest.Application.Contracts.ContextApplication;

namespace CleanArchitecture.PracticalTest.Application.Services
{
    public class SimpleLocalizer : ILocalizer
    {
        // Indexador base
        public string this[string key] => key;

        public string this[string key, params object[] args]
            => string.Format(key, args);

        public string GetValidationMessage(string key, params object[] args)
            => string.Format(key, args);

        public string GetLoggerMessage(string key, params object[] args)
            => string.Format(key, args);

        public string GetExceptionMessage(string key, params object[] args)
            => string.Format(key, args);

        public string GetResponseMessage(string key, params object[] args)
            => string.Format(key, args);

        public string GetDomainConcept(string key, params object[] args)
            => string.Format(key, args);

        public string GetEnumValue(string key, params object[] args)
            => string.Format(key, args);
    }
}

