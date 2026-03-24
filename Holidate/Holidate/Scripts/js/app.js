// --- 1. TEMA VE NAVIGASYON (DEĞİŞMEDİ) ---
(function utils() {
    const saved = localStorage.getItem('holidate-theme') || 'dark';
    document.documentElement.setAttribute('data-theme', saved);

    const yearEl = document.getElementById('year');
    if (yearEl) yearEl.textContent = new Date().getFullYear();
})();

// --- 2. ANA ARAMA VE LOCALSTORAGE KAYIT (INDEX SAYFASI) ---
(function searchLogic() {
    const form = document.getElementById('searchForm');
    if (!form) return;

    const input = document.getElementById('q');
    const checkInInput = document.querySelector('input[name="checkIn"]');
    const checkOutInput = document.querySelector('input[name="checkOut"]');
    const adultsInput = document.getElementById('adults');
    const childrenInput = document.getElementById('children');

    form.addEventListener('submit', (e) => {
        e.preventDefault();

        const ci = checkInInput?.value;
        const co = checkOutInput?.value;
        const ad = parseInt(adultsInput?.value || "2");
        const ch = parseInt(childrenInput?.value || "0");
        const city = input.value.trim();

        if (!city) { input.focus(); return; }

        // Gece sayısını hesapla
        let nightCount = 1;
        if (ci && co) {
            const diff = Math.ceil((new Date(co) - new Date(ci)) / (1000 * 60 * 60 * 24));
            nightCount = diff > 0 ? diff : 1;
        }

        // TÜM SAYFALARIN OKUYACAĞI ORTAK VERİ SETİ
        localStorage.setItem('holidate_city', city);
        localStorage.setItem('holidate_checkIn', ci || "");
        localStorage.setItem('holidate_checkOut', co || "");
        localStorage.setItem('holidate_adults', ad);
        localStorage.setItem('holidate_children', ch);
        localStorage.setItem('holidate_nights', nightCount);

        const root = (window.appRoot || '/');
        window.location.href = `${root}Home/Hotel_List?city=${encodeURIComponent(city)}`;
    });
})();

// --- 3. LİSTELEME VE FİYAT HESAPLAMA (HOTEL_LIST & INDEX CARDS) ---
(function renderCards() {
    const wrap = document.getElementById('cards'); // Index'teki kartlar
    const listWrap = document.getElementById('hotelListContainer'); // Eğer Hotel_List'te de JS kullanıyorsan

    const root = (window.appRoot || '/');
    const nights = parseInt(localStorage.getItem('holidate_nights') || '1');
    const adults = parseInt(localStorage.getItem('holidate_adults') || '2');
    const children = parseInt(localStorage.getItem('holidate_children') || '0');
    const totalP = adults + children;

    // Index sayfasındaki popüler destinasyonlar verisi
    const mockData = [
        { name: 'Antalya', tag: 'beach', price: 2499, img: root + 'Content/img/antalya.jpeg' },
        { name: 'Muğla', tag: 'beach', price: 2999, img: root + 'Content/img/bodrum.jpeg' },
        { name: 'Nevşehir', tag: 'nature', price: 2199, img: root + 'Content/img/kapadokya.jpeg' },
        { name: 'İstanbul', tag: 'city', price: 1899, img: root + 'Content/img/istanbul.jpeg' }
    ];

    if (wrap) {
        wrap.innerHTML = mockData.map(item => {
            const calcPrice = item.price * nights * totalP;
            return `
                <article class="card">
                    <img src="${item.img}" alt="${item.name}" loading="lazy"/>
                    <div class="meta">
                      <div>
                        <strong>${item.name}</strong>
                        <small style="color:darkgreen; font-weight:bold;">
                            ${nights} Gece, ${totalP} Kişi: ${calcPrice.toLocaleString('tr-TR')} TL
                        </small>
                      </div>
                      <button class="chip explore-btn" type="button" onclick="location.href='${root}Home/Hotel_List?city=${item.name}'">İncele</button>
                    </div>
                </article>`;
        }).join('');
    }

    // Hotel_List sayfasındaki gerçek otellerin fiyatlarını güncelle
    const hotelCards = document.querySelectorAll('.hotel-card'); // View'daki otel kartlarının class'ı
    hotelCards.forEach(card => {
        const basePrice = parseFloat(card.getAttribute('data-base-price'));
        const priceDisplay = card.querySelector('.hotel-price-display');
        if (basePrice && priceDisplay) {
            const total = basePrice * nights * totalP;
            priceDisplay.innerHTML = `<strong>${total.toLocaleString('tr-TR')} ₺</strong><br><small>${nights} Gece, ${totalP} Kişi</small>`;
        }
    });
})();

// --- 4. OTEL DETAY (HOTEL_INFO) BAĞLANTISI ---
(function hotelInfoLogic() {
    // Bu kısım Hotel_Info.cshtml içinde veya globalde olabilir
    const nights = parseInt(localStorage.getItem('holidate_nights') || '1');
    const adults = parseInt(localStorage.getItem('holidate_adults') || '2');
    const children = parseInt(localStorage.getItem('holidate_children') || '0');

    // Formdaki hidden inputları doldur (Payment aşaması için kritik)
    const hdNights = document.getElementById('hdNights');
    const hdAdults = document.getElementById('hdAdults');
    const hdChildren = document.getElementById('hdChildren');

    if (hdNights) hdNights.value = nights;
    if (hdAdults) hdAdults.value = adults;
    if (hdChildren) hdChildren.value = children;
})();