-- =============================================================================
-- Little Brother — management database init script
-- Uses pgcrypto bcrypt (standard postgres:15, no extra extensions needed).
-- =============================================================================

CREATE EXTENSION IF NOT EXISTS pgcrypto;

-- ── Tables ────────────────────────────────────────────────────────────────────

CREATE TABLE IF NOT EXISTS login (
    client_id      TEXT        DEFAULT encode(gen_random_bytes(16), 'hex') PRIMARY KEY,
    received_time  TIMESTAMP   DEFAULT current_timestamp,
    username       VARCHAR(20) NOT NULL UNIQUE,
    password_hash  TEXT        NOT NULL,
    password_salt  TEXT
);

CREATE TABLE IF NOT EXISTS connected_computer (
    client_id   TEXT NOT NULL,
    computer_id TEXT NOT NULL UNIQUE PRIMARY KEY,
    FOREIGN KEY (client_id) REFERENCES login(client_id)
);

CREATE TABLE IF NOT EXISTS user_data (
    client_id   TEXT        NOT NULL,
    firstname   VARCHAR(20) NOT NULL DEFAULT '',
    lastname    VARCHAR(20) NOT NULL DEFAULT '',
    description TEXT        NOT NULL DEFAULT '',
    FOREIGN KEY (client_id) REFERENCES login(client_id)
);

CREATE TABLE IF NOT EXISTS agent_data (
    computer_id         TEXT        NOT NULL,
    client_id           TEXT,
    name                VARCHAR(30),
    is_online           BOOLEAN     NOT NULL DEFAULT FALSE,
    is_require_support  BOOLEAN     NOT NULL DEFAULT FALSE,
    version             VARCHAR(20) NOT NULL,
    description         TEXT        NOT NULL DEFAULT '',
    problem_description TEXT,
    FOREIGN KEY (computer_id) REFERENCES connected_computer(computer_id),
    FOREIGN KEY (client_id)   REFERENCES login(client_id)
);

-- ── Password hashing (bcrypt via pgcrypto) ────────────────────────────────────

CREATE OR REPLACE FUNCTION hash_password_bcrypt()
RETURNS TRIGGER AS $$
BEGIN
    IF TG_OP = 'INSERT' OR NEW.password_hash IS DISTINCT FROM OLD.password_hash THEN
        NEW.password_hash := crypt(NEW.password_hash, gen_salt('bf', 10));
        NEW.password_salt := NULL;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql SECURITY DEFINER;

CREATE OR REPLACE TRIGGER trg_hash_password
BEFORE INSERT OR UPDATE OF password_hash
ON login
FOR EACH ROW
EXECUTE FUNCTION hash_password_bcrypt();

CREATE OR REPLACE FUNCTION verify_password(
    p_username  VARCHAR(20),
    p_plaintext TEXT
) RETURNS BOOLEAN AS $$
DECLARE
    v_hash TEXT;
BEGIN
    SELECT password_hash INTO v_hash FROM login WHERE username = p_username;
    IF NOT FOUND THEN RETURN FALSE; END IF;
    RETURN (v_hash = crypt(p_plaintext, v_hash));
END;
$$ LANGUAGE plpgsql SECURITY DEFINER;

-- ── User registration ─────────────────────────────────────────────────────────

CREATE OR REPLACE FUNCTION register_user(
    p_username    VARCHAR(20),
    p_password    TEXT,
    p_firstname   VARCHAR(20) DEFAULT '',
    p_lastname    VARCHAR(20) DEFAULT '',
    p_description TEXT        DEFAULT ''
)
RETURNS TEXT AS $$
DECLARE
    v_client_id TEXT;
BEGIN
    IF EXISTS (SELECT 1 FROM login WHERE LOWER(username) = LOWER(p_username)) THEN
        RETURN 'USERNAME_TAKEN';
    END IF;

    INSERT INTO login (username, password_hash)
    VALUES (p_username, p_password)
    RETURNING client_id INTO v_client_id;

    INSERT INTO user_data (client_id, firstname, lastname, description)
    VALUES (v_client_id,
        COALESCE(NULLIF(TRIM(p_firstname),   ''), ''),
        COALESCE(NULLIF(TRIM(p_lastname),    ''), ''),
        COALESCE(NULLIF(TRIM(p_description), ''), ''));

    RETURN 'REGISTER_SUCCESS';
EXCEPTION WHEN OTHERS THEN
    RETURN 'REGISTER_ERROR_' || SQLERRM;
END;
$$ LANGUAGE plpgsql SECURITY DEFINER;

-- ── Agent support helpers ─────────────────────────────────────────────────────

CREATE OR REPLACE FUNCTION set_agent_support(p_computer_id TEXT, p_problem_description TEXT)
RETURNS TEXT AS $$
BEGIN
    UPDATE agent_data SET is_require_support = TRUE, problem_description = p_problem_description
    WHERE computer_id = p_computer_id;
    IF NOT FOUND THEN RETURN 'SUPPORT_ERROR_agent not found'; END IF;
    RETURN 'OK';
EXCEPTION WHEN OTHERS THEN RETURN 'SUPPORT_ERROR_' || SQLERRM;
END;
$$ LANGUAGE plpgsql SECURITY DEFINER;

CREATE OR REPLACE FUNCTION clear_agent_support(p_computer_id TEXT)
RETURNS TEXT AS $$
BEGIN
    UPDATE agent_data SET is_require_support = FALSE, problem_description = ''
    WHERE computer_id = p_computer_id;
    IF NOT FOUND THEN RETURN 'SUPPORT_ERROR_agent not found'; END IF;
    RETURN 'OK';
EXCEPTION WHEN OTHERS THEN RETURN 'SUPPORT_ERROR_' || SQLERRM;
END;
$$ LANGUAGE plpgsql SECURITY DEFINER;