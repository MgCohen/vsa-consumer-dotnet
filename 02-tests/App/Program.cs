using Umpire.Hosts.Web;
using Umpire.Kernels;
using Tested.Host;

return await AppBuilder<TestedApp>.WithHost(new WebHost(args)).Run();
