using System;

namespace EApi.Data;

public class People
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Sex { get; set; }
    public required string Age { get; set; }
    public DateTime Brithdate { get; set; }
    public required string Phone_number { get; set; }
    

}