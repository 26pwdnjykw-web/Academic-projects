SELECT
    name,
    state_desc,
    physical_name
FROM sys.master_files
WHERE database_id > 4;