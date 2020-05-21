module Biometrics
open Units

type Sex =
    | Male
    | Female
    | Other of string

type Age = Age of Duration