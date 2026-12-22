com.marcinandrzejewski.providers

# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com)
and this project adheres to [Semantic Versioning](https://semver.org).

## [1.1.0] - 2026-12-22
### Added
- Integration with Singletons package. (`SingletonProviderGeneric`, `SingletonMonoProviderGeneric`)
- Integration with ServiceLocators package. (`ServiceProviderGeneric`)

## [1.0.0] - 2026-12-17
### Added
- Generic provider interface. (`IProviderGeneric`)
- Provider for value types. (`ValueProviderGeneric`)
- Provider for serializable class types. (`SerializableClassProviderGeneric`)
- Provider for non-serializable class types.(`NonSerializableClassProviderGeneric`)