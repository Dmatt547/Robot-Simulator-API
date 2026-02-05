-- #####################################################
-- USER TABLE
-- #####################################################
CREATE TABLE IF NOT EXISTS public.users
(
    id integer NOT NULL DEFAULT nextval('users_id_seq'::regclass),
    email text COLLATE pg_catalog."default" NOT NULL,
    first_name text COLLATE pg_catalog."default" NOT NULL,
    last_name text COLLATE pg_catalog."default" NOT NULL,
    password_hash text COLLATE pg_catalog."default" NOT NULL,
    description text COLLATE pg_catalog."default",
    role text COLLATE pg_catalog."default",
    created_date timestamp without time zone NOT NULL,
    modified_date timestamp without time zone NOT NULL,
    CONSTRAINT users_pkey PRIMARY KEY (id)
)

TABLESPACE pg_default;

ALTER TABLE public.users
    OWNER to postgres;

-- #####################################################
-- -- ROBOTCOMMAND TABLE
-- #####################################################
CREATE TABLE IF NOT EXISTS public.robotcommand
(
    id integer NOT NULL DEFAULT nextval('robotcommand_new_id_seq1'::regclass),
    name text COLLATE pg_catalog."default",
    description text COLLATE pg_catalog."default",
    ismovecommand boolean,
    createddate timestamp without time zone,
    modifieddate timestamp without time zone,
    CONSTRAINT robotcommand_new_pkey1 PRIMARY KEY (id)
)

TABLESPACE pg_default;

ALTER TABLE public.robotcommand
    OWNER to postgres;

-- #####################################################
-- MAP TABLE
-- #####################################################
CREATE TABLE IF NOT EXISTS public.map
(
    id integer NOT NULL GENERATED ALWAYS AS IDENTITY ( INCREMENT 1 MINVALUE 1 MAXVALUE 2147483647 CACHE 1 ),
    name character varying(100) COLLATE pg_catalog."default" NOT NULL,
    rows integer NOT NULL,
    columns integer NOT NULL,
    description text COLLATE pg_catalog."default",
    createddate timestamp without time zone,
    modifieddate timestamp without time zone,
    issquare boolean DEFAULT false,
    CONSTRAINT map_pkey PRIMARY KEY (id)
)

TABLESPACE pg_default;

ALTER TABLE public.map
    OWNER to postgres;
