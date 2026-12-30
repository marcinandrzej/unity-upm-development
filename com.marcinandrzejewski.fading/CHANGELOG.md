com.marcinandrzejewski.fading

# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com)
and this project adheres to [Semantic Versioning](https://semver.org).

## [1.0.0] - 2026-12-26
This is the first release of the package.
### Added
- Fade operations error code flag along with helper functions. (`EResultFlag`, `EResultFlagExtensions`)
- Fade state and logic management. (`Fade`, `EFadeState`)
- Fade value calculation contract and use case. (`IFadeInterpolation`, `LinearInterpolation`, `EaseOInQuadInterpolation`, `EaseOutQuadInterpolation`)
- Fade channel state and logic management. (`FadeChannel`, `EChannelMask`, `EChannelMaskExtension`, `EChannelUpdateFlag`)
- Fade listener contract. (`IFadeListener`, `CanvasGroupFadeListenerGeneric`)
- Fade system management contracts. (`IFadeControl`, `IChannelControl`, `IChannelRegistry`, `IListenerControl`, `IListenerRegistry`, `ITickControl`)
- Fade system manager and runtime controller. (`IFadeManager`, `IFadeManagerRuntime`, `FadeManager`, `FadeManagerRuntime`)
- Provider dependant, canvas group based, abstraction of fade listener. (`CanvasGroupFadeListenerGeneric`)