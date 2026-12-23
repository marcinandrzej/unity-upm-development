com.marcinandrzejewski.scenes

# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com),
and this project adheres to [Semantic Versioning](https://semver.org).

## [1.0.0] - 2026-12-23
This is the first release of the package.
### Added
- Scene operations error code flag along with helper functions. (`EResultFlag`, `EResultFlagExtensions`)
- Scene manager generic contract. (`ISceneManagerGeneric`)
- Scene manager generic implementation. (`SceneManagerGeneric`)
- Scene loader generic contract. (`ISceneLoaderGeneric`)
- Scene loader generic implementation for builtin workflow. (`IAddressableSceneData`, `AddressableSceneLoaderGeneric`)
- Scene loader generic implementation for addressables workflow. (`IBuiltInSceneData`, `BuiltInSceneLoaderGeneric`)