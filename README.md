## .NET Garbage Collector (GC) İncelemesi

Garbage Collector .NET runtime'ının otomatik bellek yönetimi mekanizmasıdır. Uygulamanın artık ihtiyaç duymadığı nesneleri tespit eder ve belleklerini serbest bırakır. Bu sayede geliştiriciler manuel bellek yönetimi ile uğraşmak zorunda kalmaz.

GC olmasaydı, uygulamanın bellek kullanımı sürekli artar ve sonunda OutOfMemoryException oluşurdu. GC olmayan dillerde, geliştirici bellek allocation ve deallocation'ı kendisi yönetmek zorundadır.

Konuyu daha iyi anlayabilmek için bilinmesi gereken kavramlar.

1-) Stack, Heap - JIT(Just-In-Time Compiler)

2-) Destructure, Finalizer

3-) Large Object Heap(LOH)

4-) Managed vs Unmanaged Resources

5-) Memory Leak




## Garbage Collector Nasıl Çalışır?

