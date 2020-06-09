include("GTypes.jl")
using CSV
using DataFrames

function loader(path)
    CSV.read(path)
end

function extract_shape(df::DataFrame, shape)
    terminal_rows = filter(row -> row[:Name] == shape, df)
    dict = Dict{Int64,String}()
    for row in eachrow(terminal_rows)
        dict[row[:Id]] = row["Text Area 1"]
    end
    dict
end

df = loader("data/Abdominal Aortic Aneurysm/Abdominal Aortic Aneurysm.csv")
terminals = extract_shape(df, "Terminator")
decisions = extract_shape(df, "Decision")
processes = extract_shape(df, "Process")
