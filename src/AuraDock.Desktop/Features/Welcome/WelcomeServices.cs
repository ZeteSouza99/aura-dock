using AuraDock.UseCases.AppUpdates;
using AuraDock.UseCases.Computer.Programs;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Welcome;

namespace AuraDock.Desktop.Features.Welcome;

internal sealed record WelcomeServices(WelcomeOpening Opening, ReleaseNotesReader Notes, IStartupApps Startup, UpdateNotice Notice, ISystemActions System, string Version);
