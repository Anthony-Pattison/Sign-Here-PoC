public class ContractVariables
{
    public ContractVariables(contractPay payArg, contractLength lenArg, contractBenefits beneArg) 
    {
        payValue = payArg;
        lenValue = lenArg;
        beneValue = beneArg;
    }

    public contractPay payValue;
    public contractLength lenValue;
    public contractBenefits beneValue;
}
