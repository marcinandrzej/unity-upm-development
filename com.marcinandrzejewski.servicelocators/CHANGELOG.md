com.marcinandrzejewski.servicelocators

# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com),
and this project adheres to [Semantic Versioning](https://semver.org).

## [1.0.0] - 2026-12-22
This is the first release of the package.
### Added
- Operation error code flag along with helper functions. (`EResultFlag`, `EResultFlagExtensions`)
- Abstraction for commonly used service locator pattern. (`IServiceLocator`)
- Implementation for commonly used service locator pattern. (`ServiceLocator`)
- Singleton package dependant accessor for service locator. (`ServiceLocatorSingleton`)