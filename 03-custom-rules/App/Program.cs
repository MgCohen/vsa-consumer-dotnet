using Umpire.Hosts.Web;
using Umpire.Kernels;
using Ruled.Host;

return await AppBuilder<RuledApp>.WithHost(new WebHost(args)).Run();
