

// Muda Imagem
function changeImage(color, productId) {

    document.querySelectorAll(`#products .card-img-top[data-product="${productId}"]`).forEach(img => img.style.display = 'none');

    document.querySelectorAll(`#products .card-img-top[data-product="${productId}"][data-color="${color}"]`).forEach(img => img.style.display = 'block');

    document.querySelector(`#products .selecionar-cor[data-product="${productId}"]`).textContent = color;
}


// Seleção Cor
document.querySelectorAll('.cores-circulo').forEach(button => {
    button.addEventListener('click', () => {
        const productId = button.dataset.product;
        const color = button.dataset.color;
        changeImage(color, productId);
    });
});

// Muda Capacidade
function changeCapacity(capacity, productId) {
    document.getElementById(`selecionar-capacidade-${productId}`).textContent = capacity;
    document.querySelectorAll(`.capacidade-botao[data-product="${productId}"]`).forEach(btn =>
        btn.classList.remove('selecionada'));
    document.querySelector(`.capacidade-botao[data-capacidade="${capacity}"][data-product="${productId}"]`).classList.add('selecionada');
}

// Seleção Capacidade
document.querySelectorAll('.capacidade-botao').forEach(button => {
    button.addEventListener('click', () => {
        changeCapacity(button.dataset.capacidade, button.dataset.product);
    });
});


// Filtra Produtos
function filterProducts() {
    const searchQuery = document.getElementById('searchBar').value.toLowerCase();
    document.querySelectorAll('.card').forEach(card => {
        card.style.display = card.querySelector('.card-title').textContent.toLowerCase().includes(searchQuery) ? '' : 'none';
    });
}

// Menu Hambúrguer
document.getElementById("hamburguer").addEventListener("click", function () {
    const menu = document.querySelector(".informacao");
    menu.classList.toggle("active");
});

