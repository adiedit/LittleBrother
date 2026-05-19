namespace ServerConfig
{
    /// <summary>
    /// Central configuration for all components.
    ///
    /// Server / Docker  → values come from environment variables.
    /// Agent / Client / Installer (Windows) → values come from a "server.cfg"
    ///   file that sits next to the executable.
    ///
    /// Priority order:  env var  >  server.cfg  >  built-in default.
    /// </summary>
    public static class AppConfig
    {
        // ── server.cfg file name (next to the exe on Windows clients) ─────────
        private const string ConfigFile = "server.cfg";

        // ─────────────────────────────────────────────────────────────────────
        // NETWORK — used by Agent, Client, and Installer to reach the server
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>IP address or hostname of the server.</summary>
        public static string ServerHost => ReadValue("SERVER_HOST", "host", "localhost");

        // ─────────────────────────────────────────────────────────────────────
        // DATABASE — used only by the server process
        // ─────────────────────────────────────────────────────────────────────

        public static string PostgresHost => Env("POSTGRES_HOST", "localhost");
        public static string PostgresPort => Env("POSTGRES_PORT", "5432");
        public static string PostgresUser => Env("POSTGRES_USER", "postgres");
        public static string PostgresPassword => Env("POSTGRES_PASSWORD", "postgres");

        /// <summary>Npgsql connection string for the management database.</summary>
        public static string ManagementConnectionString =>
            $"Host={PostgresHost};Port={PostgresPort};" +
            $"Username={PostgresUser};Password={PostgresPassword};" +
            $"Database=management;Pooling=true;MinPoolSize=1;MaxPoolSize=20;Timeout=30";

        /// <summary>Npgsql connection string for a per-agent database.</summary>
        public static string AgentConnectionString(string agentId) =>
            $"Host={PostgresHost};Port={PostgresPort};" +
            $"Username={PostgresUser};Password={PostgresPassword};" +
            $"Database=d{agentId};Pooling=true;MinPoolSize=1;MaxPoolSize=10;Timeout=30";

        // ─────────────────────────────────────────────────────────────────────
        // ADMIN CREDENTIALS — used only by the server process
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>Username for the server admin panel. Set via ADMIN_USERNAME env var.</summary>
        public static string AdminUsername => Env("ADMIN_USERNAME", "admin");

        /// <summary>Password for the server admin panel. Set via ADMIN_PASSWORD env var.</summary>
        public static string AdminPassword => Env("ADMIN_PASSWORD", "changeme_set_ADMIN_PASSWORD");

        // ─────────────────────────────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Reads a value by checking (in order):
        ///   1. The environment variable <paramref name="envVar"/>
        ///   2. The key <paramref name="fileKey"/> inside server.cfg
        ///   3. The <paramref name="fallback"/> default
        /// </summary>
        private static string ReadValue(string envVar, string fileKey, string fallback)
        {
            // 1. Environment variable (Docker / AWS)
            string? env = Environment.GetEnvironmentVariable(envVar);
            if (!string.IsNullOrWhiteSpace(env)) return env.Trim();

            // 2. server.cfg file (Windows agent/client/installer)
            if (File.Exists(ConfigFile))
            {
                foreach (string line in File.ReadAllLines(ConfigFile))
                {
                    string trimmed = line.Trim();
                    if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith('#')) continue;

                    string prefix = fileKey + "=";
                    if (trimmed.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                        return trimmed[prefix.Length..].Trim();
                }
            }

            // 3. Default
            return fallback;
        }

        /// <summary>Reads from an environment variable with a fallback default.</summary>
        private static string Env(string envVar, string fallback) =>
            Environment.GetEnvironmentVariable(envVar)?.Trim() ?? fallback;
    }
}
