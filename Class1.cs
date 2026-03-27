using System;

public class Test
{
	private int Mid;
	private int Final;

	public const int Months = 12;
	public const int Weeks = 52;


	public int MyMId { get; } = 98;
	

}
public int MyFinal
	{
		get
		{
			return Final;
		}
		set
		{
			if (value > 0 || value < 100)
			{
				Final = value;
			}
			else
			{
				Final = 0;
			}


        }
	}

