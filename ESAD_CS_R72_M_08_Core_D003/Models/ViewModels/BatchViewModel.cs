namespace ESAD_CS_R72_M_08_Core_D003.Models.ViewModels
{
    public class BatchViewModel
    {
        public int SelectedBatch { get; set; }
        public IEnumerable<Batch>? Batches { get; set; }
        public IEnumerable<Trainee>? Trainees { get; set; }

    }
}
