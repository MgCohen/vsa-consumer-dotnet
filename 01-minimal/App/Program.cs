using Umpire.Hosts.Web;
using Umpire.Kernels;
using Minimal.Host;

return await AppBuilder<MinimalApp>.WithHost(new WebHost(args)).Run();
