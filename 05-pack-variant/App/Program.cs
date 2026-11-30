using Umpire.Hosts.Web;
using Umpire.Kernels;
using Variant.Host;

return await AppBuilder<VariantApp>.WithHost(new WebHost(args)).Run();
