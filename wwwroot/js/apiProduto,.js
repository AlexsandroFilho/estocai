document.addEventListener('DOMContentLoaded', function() {
    const form = document.getElementById('formProduto');
    
    if (form) {
        form.addEventListener('submit', async function(e) {
            e.preventDefault();
            
            const dadosDoProduto = {
                Nome: document.getElementById('Nome').value,
                Descricao: document.getElementById('Descricao').value,
                PrecoCusto: parseFloat(document.getElementById('Preco').value),
                QuantidadeEmEstoque: parseInt(document.getElementById('QuantidadeEmEstoque').value),
                UnidadeEmMedida: document.getElementById('UnidadeEmMedida').value
            };

            console.log('Enviando:', dadosDoProduto);
            
            try {
                const response = await fetch('/api/Produto', {  
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                    },
                    body: JSON.stringify(dadosDoProduto)
                });

                if (response.ok) {
                    alert('Produto criado com sucesso!');
                    form.reset();
                } else {
                    const errorData = await response.json(); 
                    console.log('Erro detalhado:', errorData);
                    alert('Erro: ' + JSON.stringify(errorData));
                }
            } catch (error) {
                console.error('Erro:', error);
                alert('Erro de conexão');
            }
        });
    }
});