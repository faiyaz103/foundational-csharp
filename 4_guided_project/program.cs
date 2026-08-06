// marks of sophia
int[] sophia = new int[5];
sophia[0]=93;
sophia[1]=87;
sophia[2]=98;
sophia[3]=95;
sophia[4]=100;

// marks of nicolas
int[] nicolas = new int[] {80, 83, 82, 88, 85};

// marks of zahirah
int[] zahirah = {84, 96, 73, 85, 79};

// marks of jeong
int[] jeong = [90, 92, 98, 100, 97];

int totalNumOfSophia=0, totalNumOfNicolas=0, totalNumOfZahirah=0,totalNumOfJeong=0;

foreach(int mark in sophia)
{
    totalNumOfSophia+=mark;
}

foreach(int mark in nicolas)
{
    totalNumOfNicolas+=mark;
}

foreach(int mark in zahirah)
{
    totalNumOfZahirah+=mark;
}

foreach(int mark in jeong)
{
    totalNumOfJeong+=mark;
}

decimal avgSophia = totalNumOfSophia/(decimal)5;
decimal avgNicolas = totalNumOfNicolas/(decimal)5;
decimal avgZahirah = totalNumOfZahirah/(decimal)5;
decimal avgJeong = totalNumOfJeong/(decimal)5;

Console.WriteLine($@"                    Student     Total Marks
                    -------     -----------
                    Sophia  :       {totalNumOfSophia}
                    Nicolas :       {totalNumOfNicolas}
                    Zahirah :       {totalNumOfZahirah}
                    Jeong   :       {totalNumOfJeong}");

Console.WriteLine($@"                    Student     Avg Marks
                    -------     -----------
                    Sophia  :       {avgSophia}
                    Nicolas :       {avgNicolas}
                    Zahirah :       {avgZahirah}
                    Jeong   :       {avgJeong}");