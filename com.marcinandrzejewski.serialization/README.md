com.marcinandrzejewski.serialization

A tool for format-agnostic file serialization in Unity that turns file exceptions into flag-based error results through pluggable exception handlers. The package separates the serialization contract from concrete file formats and platform error mapping. At the core, it provides a result flags enum with bitwise helper extensions, an exception-mapping interface, and a serializer interface covering synchronous and asynchronous single-file reads, writes, deletes, and directory loads. Alongside the core contracts, it includes a common use-case implementations.

