public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        List<string> proteins = new List<string>();

        for (int i = 0; i < strand.Length; i = i + 3)
        {
            if (i + 3 > strand.Length)
            {
                throw new ArgumentException("Incomplete codon");
            }

            string codon = strand.Substring(i, 3);
            string protein = Translate(codon);

            if (protein == "STOP")
            {
                break;
            }

            proteins.Add(protein);
        }

        return proteins.ToArray();
    }

    private static string Translate(string codon)
    {
        switch (codon)
        {
            case "AUG":
                return "Methionine";
            case "UUU":
            case "UUC":
                return "Phenylalanine";
            case "UUA":
            case "UUG":
                return "Leucine";
            case "UCU":
            case "UCC":
            case "UCA":
            case "UCG":
                return "Serine";
            case "UAU":
            case "UAC":
                return "Tyrosine";
            case "UGU":
            case "UGC":
                return "Cysteine";
            case "UGG":
                return "Tryptophan";
            case "UAA":
            case "UAG":
            case "UGA":
                return "STOP";
            default:
                throw new ArgumentException("Invalid codon");
        }
    }
}