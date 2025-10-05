using Swed64;

Swed swed = new Swed("cs2");

IntPtr client = swed.GetModuleBase("client.dll");


int dwLocalPlayerPawn = 0x1BDFD10;
int m_flFlashBangTime = 0x1614;

while (true)
{
    IntPtr localPlayerPawn = swed.ReadPointer(client, dwLocalPlayerPawn);

    float flashDuration = swed.ReadFloat(localPlayerPawn, m_flFlashBangTime);

    if (flashDuration > 0)
    {
        swed.WriteFloat(localPlayerPawn, m_flFlashBangTime, 0);
        Console.WriteLine("Evaded flash!");
    }

    Thread.Sleep(2);
}
