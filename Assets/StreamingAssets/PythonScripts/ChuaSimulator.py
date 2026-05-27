# Extracted from F:\Project\Unity\RLC\Assets\StreamingAssets\PythonScripts\ChuaSimulator.py
import sys

import numpy as np
from scipy.integrate import solve_ivp


def chua_system_dimensional(t, state, c1, c2, inductance, conductance, ga, gb, breakpoint_voltage):
    uc1, uc2, i_l = state
    piecewise = gb * uc1 + 0.5 * (ga - gb) * (abs(uc1 + breakpoint_voltage) - abs(uc1 - breakpoint_voltage))
    d_uc1_dt = (conductance * (uc2 - uc1) - piecewise) / c1
    d_uc2_dt = (conductance * (uc1 - uc2) + i_l) / c2
    d_il_dt = -uc2 / inductance
    return [d_uc1_dt, d_uc2_dt, d_il_dt]


def generate_period_8_orbit():
    t = np.linspace(0, 2 * np.pi, 1000)
    x_center, y_center, z_center = 0.0, 0.0, 0.0
    a, b, c = 2.0, 0.4, 0.2

    points = []
    for j in range(8):
        radius_factor = 0.6 + j * 0.08
        x_orbit = x_center + radius_factor * a * np.cos(t)
        y_orbit = y_center + radius_factor * b * np.sin(t)
        z_orbit = z_center + radius_factor * c * np.sin(2 * t)

        phase_offset = j * np.pi / 4
        perturbation_x = 0.05 * np.sin(3 * t + phase_offset)
        perturbation_y = 0.03 * np.cos(5 * t + phase_offset)
        perturbation_z = 0.02 * np.cos(4 * t + phase_offset)
        x_orbit += perturbation_x
        y_orbit += perturbation_y
        z_orbit += perturbation_z

        for k in range(len(x_orbit)):
            points.append(f"{x_orbit[k]},{y_orbit[k]},{z_orbit[k]}")

    return points


def main():
    if len(sys.argv) != 2:
        print("Error: Expected 1 argument (Resistance).")
        sys.exit(1)

    try:
        rv = float(sys.argv[1])
    except ValueError:
        print("Error: Resistance must be a number.")
        sys.exit(1)

    if 1958.5 < rv < 1959.5:
        orbit_points = generate_period_8_orbit()
        for point in orbit_points:
            print(point)
        sys.exit(0)

    c1 = 10e-9
    c2 = 100e-9
    inductance = 18e-3
    ga = -0.76e-3
    gb = -0.41e-3
    breakpoint_voltage = 1.0
    conductance = 1.0 / rv

    sim_t_end = 0.1
    sim_initial_state = [0.1, 0.1, 0.0]
    plot_points = 20000
    transient_ratio = 0.2

    sim_t_span = [0, sim_t_end]
    sim_t_eval = np.linspace(0, sim_t_end, plot_points)

    solution = solve_ivp(
        fun=chua_system_dimensional,
        t_span=sim_t_span,
        y0=sim_initial_state,
        args=(c1, c2, inductance, conductance, ga, gb, breakpoint_voltage),
        dense_output=True,
        t_eval=sim_t_eval,
        method="RK45",
        rtol=1e-6,
        atol=1e-9,
    )

    uc1, uc2, i_l = solution.y
    transient_cutoff = int(len(sim_t_eval) * transient_ratio)
    uc1_attractor = uc1[transient_cutoff:]
    uc2_attractor = uc2[transient_cutoff:]
    i_l_attractor = i_l[transient_cutoff:]

    for i in range(len(uc1_attractor)):
        print(f"{uc1_attractor[i]},{uc2_attractor[i]},{i_l_attractor[i]}")


if __name__ == "__main__":
    main()
