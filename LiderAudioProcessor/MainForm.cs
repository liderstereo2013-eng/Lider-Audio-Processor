using NAudio.Wave;
namespace LiderAudioProcessor;
public sealed class MainForm : Form
{
    readonly ComboBox inputs = new() { DropDownStyle=ComboBoxStyle.DropDownList, Width=380 };
    readonly ComboBox outputs = new() { DropDownStyle=ComboBoxStyle.DropDownList, Width=380 };
    readonly Label status = new() { AutoSize=true, Text="Preparado — detenido" };
    readonly TrackBar music = new() { Minimum=0, Maximum=150, Value=100, Width=320 };
    readonly TrackBar voice = new() { Minimum=0, Maximum=150, Value=100, Width=320 };
    readonly TrackBar duck = new() { Minimum=0, Maximum=18, Value=8, Width=320 };
    readonly CheckBox ducking = new() { Text="Ducking automático", Checked=true, AutoSize=true };
    public MainForm()
    {
        Text="LÍDER AUDIO PROCESSOR"; Width=520; Height=570;
        var p=new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.TopDown, WrapContents=false, AutoScroll=true, Padding=new Padding(18) };
        Controls.Add(p);
        p.Controls.Add(new Label { Text="LÍDER AUDIO PROCESSOR", AutoSize=true, Font=new Font("Segoe UI",19,FontStyle.Bold), ForeColor=Color.DeepSkyBlue });
        p.Controls.Add(new Label { Text="Prototipo de interfaz para Windows 10/11", AutoSize=true });
        Add(p,"Entrada de micrófono / consola");
        for(int i=0;i<WaveIn.DeviceCount;i++) inputs.Items.Add($"{i} — {WaveIn.GetCapabilities(i).ProductName}");
        if(inputs.Items.Count>0) inputs.SelectedIndex=0;
        p.Controls.Add(inputs);
        Add(p,"Salida de audio (elige Sound Blaster / salida RCA)");
        for(int i=0;i<WaveOut.DeviceCount;i++) outputs.Items.Add($"{i} — {WaveOut.GetCapabilities(i).ProductName}");
        if(outputs.Items.Count>0) outputs.SelectedIndex=0;
        p.Controls.Add(outputs);
        Add(p,"Nivel de música"); p.Controls.Add(music);
        Add(p,"Nivel de micrófono"); p.Controls.Add(voice);
        Add(p,"Reducción de música al hablar (dB)"); p.Controls.Add(duck);
        p.Controls.Add(ducking);
        var b=new Button { Text="Comprobar dispositivos", AutoSize=true };
        b.Click+=(_,_)=>MessageBox.Show($"Entradas detectadas: {WaveIn.DeviceCount}\nSalidas detectadas: {WaveOut.DeviceCount}\n\nEsta versión es una interfaz preliminar; todavía no enruta ni procesa audio.");
        p.Controls.Add(b); p.Controls.Add(status);
        p.Controls.Add(new Label { AutoSize=true, MaximumSize=new Size(450,0), Text="Aviso: esta compilación de interfaz NO es apta para emisión. Aún falta integrar la captura simultánea de Zara Radio y micrófono, la mezcla DSP, Ducking funcional, salida VB-CABLE y pruebas de latencia/realimentación." });
    }
    static void Add(Control p,string s)=>p.Controls.Add(new Label { Text=s, AutoSize=true, Padding=new Padding(0,10,0,2) });
}
