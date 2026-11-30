using Terminal.Host;
using Umpire.Hosts.Console;
using Umpire.Kernels;

return await AppBuilder<TerminalApp>.WithHost(new ConsoleHost(args)).Run();
