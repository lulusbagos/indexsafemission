-- Create SIMPER Schedule Table
CREATE TABLE IF NOT EXISTS public.tb_simper_schedule
(
    id bigserial NOT NULL,
    simper_id bigint NOT NULL,
    req_id character varying(100) COLLATE pg_catalog."default",
    employee_id character varying(50) COLLATE pg_catalog."default",
    schedule_date date NOT NULL,
    schedule_time time without time zone NOT NULL,
    location character varying(255) COLLATE pg_catalog."default",
    test_type character varying(50) COLLATE pg_catalog."default" DEFAULT 'BOTH'::character varying,
    notes text COLLATE pg_catalog."default",
    status character varying(50) COLLATE pg_catalog."default" DEFAULT 'SCHEDULED'::character varying,
    result character varying(50) COLLATE pg_catalog."default",
    score_theory integer,
    score_practice integer,
    created_by character varying(50) COLLATE pg_catalog."default",
    created_at timestamp(0) without time zone DEFAULT now(),
    updated_by character varying(50) COLLATE pg_catalog."default",
    updated_at timestamp(0) without time zone,
    CONSTRAINT tb_simper_schedule_pkey PRIMARY KEY (id),
    CONSTRAINT fk_simper_schedule_simper FOREIGN KEY (simper_id)
        REFERENCES public.tb_simper (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE CASCADE
);

-- Create index on simper_id
CREATE INDEX IF NOT EXISTS ix_tb_simper_schedule_simper_id
    ON public.tb_simper_schedule USING btree
    (simper_id ASC NULLS LAST);

-- Create index on req_id
CREATE INDEX IF NOT EXISTS ix_tb_simper_schedule_req_id
    ON public.tb_simper_schedule USING btree
    (req_id COLLATE pg_catalog."default" ASC NULLS LAST);

-- Create index on schedule_date
CREATE INDEX IF NOT EXISTS ix_tb_simper_schedule_date
    ON public.tb_simper_schedule USING btree
    (schedule_date ASC NULLS LAST);

-- Create index on status
CREATE INDEX IF NOT EXISTS ix_tb_simper_schedule_status
    ON public.tb_simper_schedule USING btree
    (status COLLATE pg_catalog."default" ASC NULLS LAST);

ALTER TABLE IF EXISTS public.tb_simper_schedule
    OWNER to postgres;

COMMENT ON TABLE public.tb_simper_schedule
    IS 'Table for SIMPER test scheduling by Admin Training';

COMMENT ON COLUMN public.tb_simper_schedule.test_type
    IS 'THEORY, PRACTICE, BOTH';

COMMENT ON COLUMN public.tb_simper_schedule.status
    IS 'SCHEDULED, COMPLETED, CANCELLED';

COMMENT ON COLUMN public.tb_simper_schedule.result
    IS 'PASS, FAIL';
