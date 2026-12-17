com.marcinandrzejewski.serialization

# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com),
and this project adheres to [Semantic Versioning](https://semver.org).

## [1.0.0] - 2026-12-17
This is the first release of the package.
### Added
- Serialization operations error code flag along with helper functions. (`EResultFlag`, `EResultFlagExtensions`)
- Serialization operations exception to error code flag translation. (`IExceptionHandler`)
- Serialization operations controller contract. (`ISerializer`)
- Common use-case for JSON serialization. (`SerializerJSON`)
- Common use-case for Windows serialization exception handling. (`ExceptionHandlerWindows`)