
using System;

public class DuplicatePlayerException : Exception
{
    public DuplicatePlayerException(int id)
        : base("A player with Id " + id + " already exists.")
    {
    }
}
