using Microsoft.AspNetCore.Components.Server.Circuits;

namespace Presentation.Components;

public class TodoCircuitHandler : CircuitHandler
{
    private static readonly List<Circuit> _circuits = new();

    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[CIRCUIT] Circuit opened: {circuit.Id}");
        lock (_circuits)
        {
            _circuits.Add(circuit);
        }
        return base.OnCircuitOpenedAsync(circuit, cancellationToken);
    }

    public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[CIRCUIT] Circuit closed: {circuit.Id}");
        lock (_circuits)
        {
            _circuits.Remove(circuit);
        }
        return base.OnCircuitClosedAsync(circuit, cancellationToken);
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[CIRCUIT] Connection down: {circuit.Id}");
        return base.OnConnectionDownAsync(circuit, cancellationToken);
    }

    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[CIRCUIT] Connection up: {circuit.Id}");
        return base.OnConnectionUpAsync(circuit, cancellationToken);
    }

    public static IReadOnlyList<Circuit> GetCircuits()
    {
        lock (_circuits)
        {
            return _circuits.ToList();
        }
    }
}
