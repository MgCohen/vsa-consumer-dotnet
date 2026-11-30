using Consumer.App.Host;
using Umpire.Hosts.Web;
using Umpire.Kernels;

return await AppBuilder<ConsumerApp>.WithHost(new WebHost(args)).Run();
